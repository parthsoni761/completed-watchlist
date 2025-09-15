// This interface defines the shape of movie search results from your backend API.
export interface MovieSearchResultDto {
  id: number;
  title: string;
  type: string;
  genres: string[];
  rating: number;
  releaseYear: number;
  description: string;
  totalEpisodes: number;
  posterUrl: string;
  trailerUrl: string;
  isOnWatchlist: boolean;
  isFavorite: boolean;
}
