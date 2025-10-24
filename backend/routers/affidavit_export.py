from fastapi import APIRouter
from pydantic import BaseModel
from fastapi.responses import FileResponse
from pathlib import Path
from datetime import datetime
from reportlab.platypus import SimpleDocTemplate, Paragraph
from reportlab.lib.styles import getSampleStyleSheet
from reportlab.lib.units import inch
from ..utils.pdf_utils import def_watermark # Import the watermark function

router = APIRouter()
EXPORT_DIR = Path("exports")
EXPORT_DIR.mkdir(exist_ok=True)

class ExportRequest(BaseModel):
    affidavit_text: str
    declarant_name: str

@router.post("/api/export-affidavit")
def export_affidavit(req: ExportRequest):
    timestamp = datetime.utcnow().strftime("%Y%m%d_%H%M%S")
    filename = f"{req.declarant_name.replace(' ', '_')}_affidavit_{timestamp}.pdf"
    file_path = EXPORT_DIR / filename

    doc = SimpleDocTemplate(str(file_path))
    styles = getSampleStyleSheet()
    story = []
    
    # Use a style that supports pre-formatted text
    pre_style = styles['Code']
    pre_style.wordWrap = 'CJK' # Allow long lines to wrap

    # Replace newlines with <br/> tags for proper line breaks in ReportLab paragraphs
    formatted_text = req.affidavit_text.replace('\n', '<br/>')
    story.append(Paragraph(formatted_text, pre_style))
    
    # Apply the watermark to the first page and all subsequent pages
    doc.build(story, onFirstPage=def_watermark, onLaterPages=def_watermark)

    return {"filename": filename}

@router.get("/api/download-affidavit/{filename}")
def download_affidavit(filename: str):
    file_path = EXPORT_DIR / filename
    if not file_path.is_file():
        return {"error": "File not found"}
    return FileResponse(file_path, media_type="application/pdf", filename=filename)