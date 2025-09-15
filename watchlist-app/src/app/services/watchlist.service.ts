import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { WatchlistItemDto, CreateWatchlistItemDto, UpdateWatchlistItemDto, WatchListItemDtoPaginatedResult } from '../models/watchlist-item';

@Injectable({
  providedIn: 'root'
})
export class WatchlistService {
  // Updated to match the new API endpoint
  private readonly apiUrl = '/api/WatchList';

  constructor(private http: HttpClient) { }

  /**
   * Fetches a paginated and filtered list of watchlist items.
   */
  getWatchlist(
    filters: { status?: string; type?: string; genre?: string; },
    pageNumber: number = 1,
    pageSize: number = 20
  ): Observable<WatchListItemDtoPaginatedResult> {
    let params = new HttpParams()
      .set('status', filters.status || '')
      .set('type', filters.type || '')
      .set('genre', filters.genre || '')
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<WatchListItemDtoPaginatedResult>(this.apiUrl, { params });
  }

  /**
   * Creates a new item in the watchlist.
   */
  createItem(item: CreateWatchlistItemDto): Observable<WatchlistItemDto> {
    return this.http.post<WatchlistItemDto>(this.apiUrl, item);
  }

  /**
   * Updates an existing watchlist item using a PATCH request.
   */
  updateItem(id: number, item: UpdateWatchlistItemDto): Observable<any> {
    // Changed from PUT to PATCH to match the API specification
    return this.http.patch(`${this.apiUrl}/${id}`, item);
  }

  /**
   * Deletes a watchlist item.
   */
  deleteItem(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  /**
   * Toggles the favorite status of a watchlist item.
   */
  toggleFavorite(id: number): Observable<any> {
    return this.http.patch(`${this.apiUrl}/${id}/toggleFavorite`, {});
  }
}
