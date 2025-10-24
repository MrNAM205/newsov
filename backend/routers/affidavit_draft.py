from fastapi import APIRouter
from pydantic import BaseModel
from datetime import datetime

router = APIRouter()

class AffidavitRequest(BaseModel):
    remedy_triggers: dict
    instrument_filename: str
    declarant_name: str

@router.post("/api/draft-affidavit")
def draft_affidavit(req: AffidavitRequest):
    timestamp = datetime.utcnow().isoformat()
    clauses = []

    for trigger, context in req.remedy_triggers.items():
        clauses.append(f"Further, I recognize the presence of the term ''{trigger}'' within the instrument, which invokes remedy under the protocol of {context}.")

    affidavit_body = '\n    '.join(clauses)

    affidavit = f"""
    AFFIDAVIT OF TRUTH AND SOVEREIGN REMEDY INVOCATION

    Declarant: {req.declarant_name}
    Date: {datetime.utcnow().strftime('%Y-%m-%d')}
    Regarding Instrument: {req.instrument_filename}

    I, {req.declarant_name}, a man on the land, being of lawful age and sound mind, do hereby declare and affirm the following under penalty of perjury:

    1. That I am the declarant herein and competent to testify to the matters stated.
    2. That I have reviewed the instrument referenced above.
    3. {affidavit_body}

    I affirm that this affidavit is true, correct, and complete to the best of my knowledge, and is submitted as my lawful testimony and sovereign remedy invocation.

    Executed on this day: {datetime.utcnow().strftime('%B %d, %Y')}
    
    _____________________________
    {req.declarant_name}, In Propria Persona
    """

    return {"affidavit": affidavit.strip(), "timestamp": timestamp}
