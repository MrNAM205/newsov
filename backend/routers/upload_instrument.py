from fastapi import APIRouter, UploadFile, File
from pathlib import Path
from datetime import datetime
import re

router = APIRouter()
UPLOAD_DIR = Path("uploads")
UPLOAD_DIR.mkdir(exist_ok=True)

def parse_remedy_keywords(text: str):
    triggers = {
        "bill of exchange": "UCC 3-104",
        "voucher": "offset protocol",
        "accepted for value": "discharge intent",
        "remedy": "sovereign invocation",
        "UCC": "jurisdictional overlay"
    }
    found = {k: v for k, v in triggers.items() if k in text.lower()}
    return found

@router.post("/api/upload-instrument")
async def upload_instrument(file: UploadFile = File(...)):
    timestamp = datetime.utcnow().isoformat()
    filename = f"{timestamp}_{file.filename}"
    file_path = UPLOAD_DIR / filename

    content = await file.read()
    file_path.write_bytes(content)

    # Parse remedy triggers
    text = content.decode(errors="ignore")
    triggers = parse_remedy_keywords(text)

    # TODO: Invoke Omni agent overlay with triggers
    return {
        "status": "uploaded",
        "filename": filename,
        "timestamp": timestamp,
        "remedy_triggers": triggers,
        "annotation": "Instrument parsed for sovereign remedy invocation."
    }