import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MovieSearchResultDto } from '../models/external-api-result';

@Injectable({
  providedIn: 'root'
})
export class ExternalApiService {
  private readonly apiUrl = '/api/Movies';

  constructor(private http: HttpClient) { }

  getPopular(): Observable<MovieSearchResultDto[]> {
    return this.http.get<MovieSearchResultDto[]>(`${this.apiUrl}/popular`);
  }

  search(query: string): Observable<MovieSearchResultDto[]> {
    return this.http.get<MovieSearchResultDto[]>(`${this.apiUrl}/search`, { params: { query } });
  }

  discover(genre: string, type: 'movie' | 'tv'): Observable<MovieSearchResultDto[]> {
    let params = new HttpParams().set('genre', genre).set('type', type);
    return this.http.get<MovieSearchResultDto[]>(`${this.apiUrl}/discover`, { params });
  }
}
