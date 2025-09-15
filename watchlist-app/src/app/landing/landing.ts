import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { MaterialModule } from '../material.module';
import { MatDialog } from '@angular/material/dialog';
import { ExternalApiService } from '../services/external-api.service';
import { MovieSearchResultDto } from '../models/external-api-result';
import { ContentCarouselComponent } from '../content-carousel/content-carousel';
import { AuthService } from '../services/auth.service';
import { AuthDialogComponent } from '../auth/auth-dialog/auth-dialog';


interface Carousel {
  title: string;
  items: MovieSearchResultDto[];
}
@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [CommonModule, RouterModule, MaterialModule, ContentCarouselComponent],
  templateUrl: './landing.html',
  styleUrls: ['./landing.css']
})
export class LandingComponent implements OnInit {
  public popularMovies: MovieSearchResultDto[] = [];
  public carousels: Carousel[] = [];
  public isLoading = true;
  public username: string | null = null;
  public isLoggedIn = false;

  constructor(
    private externalApiService: ExternalApiService,
    private authService: AuthService,
    private router: Router,
    private dialog: MatDialog
  ) {
    // If the user is already logged in, redirect to the dashboard
    if (this.authService.isLoggedIn()) {
      this.router.navigate(['/dashboard']);
    }
  }

  ngOnInit(): void {
    this.fetchPopular();
    this.initializeCarousels();
  }

  fetchPopular(): void {
    this.externalApiService.getPopular().subscribe(data => {
      this.popularMovies = data;
    });
  }
  initializeCarousels(): void {
    this.isLoading = true;
    // 1. Popular Carousel - This will also set the Hero item
    this.externalApiService.getPopular().subscribe(items => {
      //this.heroItem = items[0] || null; // Use the first popular item for the hero
      this.carousels.push({ title: 'Popular Picks', items: items.slice(1) }); // Use the rest for the carousel
    });

    // 2. Action Movies
    this.externalApiService.discover('Action', 'movie').subscribe(items => {
      this.carousels.push({ title: 'Action Packed Movies', items });
    });

    // 3. Sci-Fi Shows
    this.externalApiService.discover('Sci-Fi & Fantasy', 'tv').subscribe(items => {
      this.carousels.push({ title: 'Must-Watch Sci-Fi Series', items });
    });

    // 4. Comedy Movies
    this.externalApiService.discover('Comedy', 'movie').subscribe(items => {
      this.carousels.push({ title: 'Top Comedies', items });
      this.isLoading = false; // Set loading to false after the last carousel loads
    });
  }
  openAuthDialog(selectedTab: 'login' | 'signup'): void {
    const dialogRef = this.dialog.open(AuthDialogComponent, {
      width: '450px',
      backdropClass: 'auth-dialog-backdrop',
      panelClass: 'auth-dialog-container',
      data: { selectedTab }
    });

    dialogRef.afterClosed().subscribe(success => {
      if (success) {
        this.isLoggedIn = this.authService.isLoggedIn();
        this.username = this.authService.getUsername();
      }
    });
  }
  }

