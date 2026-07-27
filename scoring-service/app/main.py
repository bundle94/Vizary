import os

from fastapi import FastAPI, Header, HTTPException, status

from app.models import PredictRequest, PredictResponse
from app.scoring import predict

SHARED_SECRET = os.environ.get("SCORING_SHARED_SECRET", "CHANGE_ME_DEV_SHARED_SECRET")

app = FastAPI(
    title="Visa Consultation Scoring Service",
    description="Stateless, configurable weighted-rules eligibility scoring engine.",
    version="1.0.0",
)


def verify_secret(x_scoring_secret: str | None = Header(default=None)) -> None:
    if x_scoring_secret != SHARED_SECRET:
        raise HTTPException(status_code=status.HTTP_401_UNAUTHORIZED, detail="Invalid or missing scoring secret.")


@app.get("/health")
def health() -> dict[str, str]:
    return {"status": "ok"}


@app.post("/predict", response_model=PredictResponse)
def predict_endpoint(request: PredictRequest, x_scoring_secret: str | None = Header(default=None)) -> PredictResponse:
    verify_secret(x_scoring_secret)
    return predict(request)
