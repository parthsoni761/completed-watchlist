import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MaterialModule } from '../material.module';
import { MatProgressBar } from '@angular/material/progress-bar'

// Import services and models
import { DashboardService } from '../services/Dashboard.service';
import { DashboardDto } from '../models/Dashboard';
import { ExternalApiService } from '../services/external-api.service';
import { MovieSearchResultDto } from '../models/external-api-result';
import { ContentCarouselComponent } from '../content-carousel/content-carousel';
import { AuthService } from './../services/auth.service'
import { MatDialog } from '@angular/material/dialog';
import { ItemDetailsDialogComponent } from './../item-details/item-details-dialog';
// A type for the discovery carousels
interface Carousel {
  title: string;
  items: MovieSearchResultDto[];
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MaterialModule, ContentCarouselComponent, MatProgressBar],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.css']
})
export class DashboardComponent implements OnInit {
  // Data from your /api/Dashboard/summary endpoint
  public summaryData: DashboardDto | null = null;
  public username: string | null = null;
  // Data for the discovery carousels
  public discoveryCarousels: Carousel[] = [];

  public isLoading = true;

  constructor(
    private AuthService: AuthService,
    private dashboardService: DashboardService,
    private externalApiService: ExternalApiService,
    private dialog: MatDialog,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadDashboardData();
    this.initializeDiscoveryCarousels();
    this.username = this.AuthService.getUsername();
  }
  openDetailsDialog(item: any): void {
    this.dialog.open(ItemDetailsDialogComponent, {
      width: '700px',
      data: item
    });
  }


  // Fetches data from YOUR summary endpoint
  loadDashboardData(): void {
    this.isLoading = true;
    this.dashboardService.getSummary().subscribe({
      next: (data) => {
        this.summaryData = data;
        // Set loading to false only after all carousels are also initiated
      },
      error: (err) => {
        console.error('Failed to fetch dashboard summary', err);
        this.isLoading = false; // Stop loading on error
      }
    });
  }

  // Fetches data for the additional carousels
  initializeDiscoveryCarousels(): void {
    this.externalApiService.getPopular().subscribe(items => {
      this.discoveryCarousels.push({ title: 'Popular & Trending', items });
    });

    this.externalApiService.discover('Action', 'movie').subscribe(items => {
      this.discoveryCarousels.push({ title: 'Action Packed Movies', items });
    });

    this.externalApiService.discover('Sci-Fi & Fantasy', 'tv').subscribe(items => {
      this.discoveryCarousels.push({ title: 'Must-Watch Sci-Fi Series', items });
      this.isLoading = false; // All data has been requested
    });
  }

  // Helper functions for progress bars
  getCompletedPercentage(): number {
    if (!this.summaryData || this.summaryData.totalItems === 0) return 0;
    return (this.summaryData.completedItems / this.summaryData.totalItems) * 100;
  }

  getPendingPercentage(): number {
    if (!this.summaryData || this.summaryData.totalItems === 0) return 0;
    return (this.summaryData.pendingItems / this.summaryData.totalItems) * 100;
  }

  navigateToAdd(): void {
    this.router.navigate(['/app/watchlist']);
  }
}
