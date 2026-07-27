from app.models import PredictRequest, PredictResponse, ScoringThresholdInput

DEFAULT_OUTCOME = "NotEligible"
DEFAULT_OUTCOME_LABEL = "Not Currently Eligible"


def _classify(score: int, thresholds: list[ScoringThresholdInput]) -> tuple[str, str]:
    for threshold in thresholds:
        if threshold.min_score <= score <= threshold.max_score:
            return threshold.outcome, threshold.label
    return DEFAULT_OUTCOME, DEFAULT_OUTCOME_LABEL


def predict(request: PredictRequest) -> PredictResponse:
    """
    Deterministic, configurable weighted-rules scoring function. All the
    "intelligence" here is admin-configured factor weights and thresholds
    resolved by the caller (Postgres is the single source of truth) — this
    function is intentionally a pure compute step so it can be swapped for a
    trained model later without changing the API contract.
    """
    raw_score = sum(factor.points for factor in request.factors)
    normalized_score = max(0, min(request.max_score, raw_score))
    outcome, outcome_label = _classify(normalized_score, request.thresholds)

    return PredictResponse(
        raw_score=raw_score,
        normalized_score=normalized_score,
        outcome=outcome,
        outcome_label=outcome_label,
        breakdown=request.factors,
    )
