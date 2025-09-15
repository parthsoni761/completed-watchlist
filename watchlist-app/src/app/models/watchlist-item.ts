// src/app/models/watchlist-item.ts

// Represents a single item in the user's watchlist.
export interface WatchlistItemDto {
  id: number;
  status: string;
  isFavorite: boolean;
  userRating: number;
  completedEpisodes: number;
  movieId: number;
  tmdId: number;
  itemType: string;
  title: string;
  description: string;
  posterUrl: string;
  trailerUrl: string;
  releaseYear: number;
  rating: number;
  totalEpisodes: number;
  genres: string;
}

// DTO for creating a new watchlist item.
export interface CreateWatchlistItemDto {
  tmdId: number;
  itemType: string;
}

// DTO for updating an existing watchlist item.
export interface UpdateWatchlistItemDto {
  status?: string;
  isFavorite?: boolean;
  userRating?: number;
  completedEpisodes?: number;
}

// Represents the structure for a paginated list of watchlist items.
export interface WatchListItemDtoPaginatedResult {
  items: WatchlistItemDto[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
