export type QuestionStatus = 'pending' | 'answered' | 'published';

export type CommunityCategoryKey =
  | 'dyslexia'
  | 'dysgraphia'
  | 'dyscalculia'
  | 'attention'
  | 'general';

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface QuestionAnswer {
  id: string;
  body: string;
  specialistName: string;
  createdAt: string;
}

export interface MyQuestion {
  id: string;
  category: string;
  title: string;
  body: string;
  status: QuestionStatus;
  isPublished: boolean;
  createdAt: string;
  publishedAt?: string | null;
  answer?: QuestionAnswer | null;
}

export interface SpecialistQuestion {
  id: string;
  category: string;
  title: string;
  body: string;
  status: QuestionStatus;
  isPublished: boolean;
  createdAt: string;
  publishedAt?: string | null;
  answer?: QuestionAnswer | null;
}

export interface QuestionDetails {
  id: string;
  category: string;
  title: string;
  body: string;
  status: QuestionStatus;
  isPublished: boolean;
  createdAt: string;
  publishedAt?: string | null;
  answer?: QuestionAnswer | null;
}

export interface PublicAnswer {
  id: string;
  body: string;
  specialistName: string;
}

export interface CommunityQuestionFeedItem {
  id: string;
  category: string;
  title: string;
  body: string;
  answer: PublicAnswer;
  likeCount: number;
  likedByMe: boolean;
  publishedAt: string;
}

export interface CommunitySummary {
  key: string;
  label: string;
  blurb: string;
  publishedCount: number;
}

export interface ToggleLikeResponse {
  liked: boolean;
  likeCount: number;
}

export interface SubmitQuestionInput {
  category: string;
  title: string;
  body: string;
}
