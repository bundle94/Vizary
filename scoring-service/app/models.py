from pydantic import BaseModel, Field


class ScoringFactorInput(BaseModel):
    key: str
    label: str
    points: int


class ScoringThresholdInput(BaseModel):
    min_score: int = Field(alias="minScore")
    max_score: int = Field(alias="maxScore")
    outcome: str
    label: str

    class Config:
        populate_by_name = True


class PredictRequest(BaseModel):
    max_score: int = Field(alias="maxScore")
    factors: list[ScoringFactorInput]
    thresholds: list[ScoringThresholdInput]

    class Config:
        populate_by_name = True


class PredictResponse(BaseModel):
    raw_score: int = Field(serialization_alias="rawScore")
    normalized_score: int = Field(serialization_alias="normalizedScore")
    outcome: str
    outcome_label: str = Field(serialization_alias="outcomeLabel")
    breakdown: list[ScoringFactorInput]

    class Config:
        populate_by_name = True
