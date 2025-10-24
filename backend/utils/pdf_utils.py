from reportlab.lib.colors import Color
from reportlab.lib.units import inch

def def_watermark(canvas, doc):
    """Adds a diagonal, semi-transparent watermark to a ReportLab canvas."""
    canvas.saveState()
    canvas.setFont("Helvetica-Bold", 36)
    # Set color to light gray with 20% opacity
    canvas.setFillColor(Color(0.8, 0.8, 0.8, alpha=0.2))
    # Position in the center of a standard letter page and rotate
    canvas.translate(4.25 * inch, 5.5 * inch)
    canvas.rotate(45)
    canvas.drawCentredString(0, 0, "Affidavit of Sovereign Remedy")
    canvas.restoreState()
