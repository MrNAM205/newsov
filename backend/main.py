from fastapi import FastAPI
from .routers import remedy_log, upload_instrument, affidavit_draft, affidavit_export

app = FastAPI(
    title="Sovereign Financial Cockpit API",
    description="Backend services for the Sovereign Financial Cockpit.",
    version="0.1.0",
)

# Include the API routers
app.include_router(remedy_log.router, prefix="/api", tags=["Remedy Log"])
app.include_router(upload_instrument.router, tags=["Instrument Invocation"])
app.include_router(affidavit_draft.router, tags=["Affidavit Drafting"])
app.include_router(affidavit_export.router, tags=["Affidavit Export"])


@app.get("/")
def read_root():
    """Root endpoint providing a status message."""
    return {"message": "Sovereign Financial Cockpit Backend is running."}
