export type Role = 'Member' | 'Admin';

export interface AuthResponse {
  token: string;
  expiresAt: string;
  email: string;
  fullName: string;
  role: Role;
}

export interface MenuItemDto {
  id: string;
  label: string;
  path: string;
  icon: string;
  displayOrder: number;
  isActive: boolean;
  visibleToRoles: string;
}

export interface CountryDto {
  id: string;
  name: string;
  isoCode: string;
  riskCategory: 'None' | 'War' | 'EconomicallyUnstable' | 'Sanctioned';
}

export interface QuestionOptionDto {
  id: string;
  label: string;
  displayOrder: number;
}

export interface QuestionDto {
  id: string;
  text: string;
  displayOrder: number;
  options: QuestionOptionDto[];
}

export interface AdminQuestionOptionDto {
  id: string;
  label: string;
  scoreValue: number;
  displayOrder: number;
}

export interface AdminQuestionDto {
  id: string;
  text: string;
  displayOrder: number;
  isActive: boolean;
  options: AdminQuestionOptionDto[];
}

export interface UpsertQuestionOptionRequest {
  id: string | null;
  label: string;
  scoreValue: number;
  displayOrder: number;
}

export interface QuestionMaxScoreDto {
  questionId: string;
  text: string;
  maxOptionScore: number;
}

export interface QuestionScoreSummaryDto {
  totalMaxScore: number;
  isBalanced: boolean;
  perQuestion: QuestionMaxScoreDto[];
}

export interface ScoreBreakdownItemDto {
  label: string;
  points: number;
}

export interface ConsultationResultDto {
  sessionId: string | null;
  totalScore: number;
  outcome: 'Eligible' | 'Conditional' | 'NotEligible';
  outcomeLabel: string;
  breakdown: ScoreBreakdownItemDto[];
  persisted: boolean;
}

export interface ConsultationHistoryItemDto {
  sessionId: string;
  countryName: string;
  completedAt: string;
  totalScore: number;
  outcome: string;
}

export interface ConsultationHistoryDetailDto {
  sessionId: string;
  countryName: string;
  completedAt: string;
  totalScore: number;
  outcome: string;
  breakdown: ScoreBreakdownItemDto[];
}

export interface AdminConsultationSummaryDto {
  sessionId: string;
  userEmail: string;
  userFullName: string;
  countryName: string;
  completedAt: string;
  totalScore: number;
  outcome: string;
}

export interface UserAdminDto {
  id: string;
  email: string;
  fullName: string;
  role: Role;
  isActive: boolean;
  createdAt: string;
}

export interface ScoringFactorDto {
  id: string;
  key: string;
  description: string;
  pointsImpact: number;
  isActive: boolean;
}

export interface ThresholdDto {
  id: string;
  minScore: number;
  maxScore: number;
  outcome: string;
  label: string;
}

export interface ApiErrorResponse {
  error: string;
}
