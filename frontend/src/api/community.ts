import { apiRequest } from './client';
import type {
  CommunityQuestionFeedItem,
  CommunitySummary,
  MyQuestion,
  PagedResult,
  QuestionDetails,
  SpecialistQuestion,
  SubmitQuestionInput,
  ToggleLikeResponse,
} from '../types/community';

export const communityApi = {
  getCommunities(): Promise<CommunitySummary[]> {
    return apiRequest<CommunitySummary[]>('/api/community/communities');
  },

  getPublicQuestions(
    community = '',
    page = 1,
    pageSize = 12
  ): Promise<PagedResult<CommunityQuestionFeedItem>> {
    const params = new URLSearchParams({
      page: String(page),
      pageSize: String(pageSize),
    });
    if (community) {
      params.set('community', community);
    }
    return apiRequest<PagedResult<CommunityQuestionFeedItem>>(
      `/api/community/questions?${params.toString()}`
    );
  },

  toggleLike(questionId: string): Promise<ToggleLikeResponse> {
    return apiRequest<ToggleLikeResponse>(`/api/community/questions/${encodeURIComponent(questionId)}/like`, {
      method: 'POST',
    });
  },

  submitQuestion(input: SubmitQuestionInput): Promise<MyQuestion> {
    return apiRequest<MyQuestion>('/api/questions', {
      method: 'POST',
      body: JSON.stringify(input),
    });
  },

  getMyQuestions(page = 1, pageSize = 12): Promise<PagedResult<MyQuestion>> {
    const params = new URLSearchParams({
      page: String(page),
      pageSize: String(pageSize),
    });
    return apiRequest<PagedResult<MyQuestion>>(`/api/questions/mine?${params.toString()}`);
  },

  getOpenQuestions(
    category = '',
    page = 1,
    pageSize = 12
  ): Promise<PagedResult<SpecialistQuestion>> {
    const params = new URLSearchParams({
      page: String(page),
      pageSize: String(pageSize),
    });
    if (category) {
      params.set('category', category);
    }
    return apiRequest<PagedResult<SpecialistQuestion>>(`/api/questions/open?${params.toString()}`);
  },

  getQuestionDetails(questionId: string): Promise<QuestionDetails> {
    return apiRequest<QuestionDetails>(`/api/questions/${encodeURIComponent(questionId)}`);
  },

  submitAnswer(questionId: string, body: string): Promise<SpecialistQuestion> {
    return apiRequest<SpecialistQuestion>(
      `/api/questions/${encodeURIComponent(questionId)}/answers`,
      {
        method: 'POST',
        body: JSON.stringify({ body }),
      }
    );
  },

  getMyAnsweredQuestions(page = 1, pageSize = 12): Promise<PagedResult<SpecialistQuestion>> {
    const params = new URLSearchParams({
      page: String(page),
      pageSize: String(pageSize),
    });
    return apiRequest<PagedResult<SpecialistQuestion>>(
      `/api/questions/answered/mine?${params.toString()}`
    );
  },

  publishQuestion(questionId: string): Promise<SpecialistQuestion> {
    return apiRequest<SpecialistQuestion>(
      `/api/questions/${encodeURIComponent(questionId)}/publish`,
      {
        method: 'POST',
      }
    );
  },
};
