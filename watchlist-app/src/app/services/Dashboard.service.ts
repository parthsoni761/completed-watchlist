import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DashboardDto } from '../models/Dashboard';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private readonly apiUrl = '/api/Dashboard';

  constructor(private http: HttpClient) { }

  /**
   * Fetches the dashboard summary data.
   * This endpoint does not require a userId.
   */
  public getSummary(): Observable<DashboardDto> {
    return this.http.get<DashboardDto>(`${this.apiUrl}/summary`);
  }
}
