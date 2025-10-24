from fastapi import APIRouter
from pydantic import BaseModel

router = APIRouter()

class RemedyEntry(BaseModel):
    title: str
    description: str
    timestamp: str

remedy_log = []

@router.post("/remedy-log")
def add_entry(entry: RemedyEntry):
    remedy_log.append(entry)
    return {"status": "added", "entry": entry}

@router.get("/remedy-log")
def get_entries():
    return remedy_log
