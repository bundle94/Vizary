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
  isGeneral: boolean;
  countryIds: string[];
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
  isGeneral: boolean;
}

export interface CountryScoreSummaryDto {
  countryId: string;
  countryName: string;
  countrySpecificMaxScore: number;
  totalMaxScore: number;
  isBalanced: boolean;
}

export interface QuestionScoreSummaryDto {
  generalMaxScore: number;
  generalIsBalanced: boolean;
  perQuestion: QuestionMaxScoreDto[];
  perCountry: CountryScoreSummaryDto[];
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
  originCountryName: string;
  destinationCountryName: string;
  completedAt: string;
  totalScore: number;
  outcome: string;
}

export interface ConsultationHistoryDetailDto {
  sessionId: string;
  originCountryName: string;
  destinationCountryName: string;
  completedAt: string;
  totalScore: number;
  outcome: string;
  breakdown: ScoreBreakdownItemDto[];
}

export interface AdminConsultationSummaryDto {
  sessionId: string;
  userEmail: string;
  userFullName: string;
  originCountryName: string;
  destinationCountryName: string;
  completedAt: string;
  totalScore: number;
  outcome: string;
}

export type ConsultationStatsGranularity = 'Month' | 'Day' | 'Last7Days' | 'Year';

export interface ConsultationStatsBucketDto {
  label: string;
  savedCount: number;
  guestCount: number;
}

export interface ConsultationStatsDto {
  granularity: ConsultationStatsGranularity;
  buckets: ConsultationStatsBucketDto[];
}

export interface CountryTravelCountDto {
  countryName: string;
  count: number;
}

export interface TopCountriesDto {
  topDestinations: CountryTravelCountDto[];
  topOrigins: CountryTravelCountDto[];
}

export interface GuestConsultationCountDto {
  count: number;
}

export interface TestimonialDto {
  id: string;
  authorName: string;
  message: string;
  displayOrder: number;
  isActive: boolean;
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

export interface RuleDto {
  id: string;
  toCountryId: string;
  fromCountryIds: string[];
  message: string;
}

export interface AdminRuleDto {
  id: string;
  key: string;
  toCountryId: string;
  fromCountryIds: string[];
  message: string;
  isActive: boolean;
}

export interface PublicFeeDto {
  key: string;
  amount: number;
  currency: string;
}

export interface FeeDto {
  id: string;
  key: string;
  amount: number;
  currency: string;
  isActive: boolean;
}

export interface InitializePaymentResponse {
  reference: string;
  accessCode: string;
  authorizationUrl: string;
  publicKey: string;
  amount: number;
  currency: string;
}

export interface VerifyPaymentResponse {
  verified: boolean;
  status: string;
}

export interface BookingUrlResponse {
  url: string;
}

export interface PaymentGatewayDto {
  id: string;
  name: string;
  isActive: boolean;
  isSelectable: boolean;
}

export interface SchedulingPlatformDto {
  id: string;
  name: string;
  isActive: boolean;
}

export interface AdminPaymentDto {
  reference: string;
  feeKey: string;
  fullName: string;
  email: string;
  amount: number;
  currency: string;
  paidAt: string;
  gateway: string;
}

export interface PaymentTotalDto {
  currency: string;
  totalAmount: number;
}

export interface ScheduleConsultationResponse {
  consultationId: string;
}

export interface AdminConsultationDto {
  inviteeName: string;
  inviteeEmail: string;
  consultationType: string;
  scheduledAt: string;
  hostName: string;
  paymentReference: string;
}

export interface ApiErrorResponse {
  error: string;
}
