import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MaterialModule } from '../material.module';
import { debounceTime, distinctUntilChanged, switchMap, tap } from 'rxjs/operators';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ExternalApiService } from '../services/external-api.service';
import { MovieSearchResultDto } from '../models/external-api-result';
import { CreateWatchlistItemDto } from '../models/watchlist-item';
import { WatchlistService } from '../services/watchlist.service';
//import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar'; // Import MatSnackBar

import { MatDialog } from '@angular/material/dialog'
import { AuthDialogComponent } from '../auth/auth-dialog/auth-dialog';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule, RouterModule],
  templateUrl: './navbar.html',
  styleUrls: ['./navbar.css']
})
export class NavbarComponent implements OnInit {
  public username: string | null = null;
  public isLoggedIn = false;
  public searchControl = new FormControl('');
  public searchResults: MovieSearchResultDto[] = [];
  public isSearchLoading = false;

  constructor(
    public authService: AuthService,
    public dialog: MatDialog,
    private externalApiService: ExternalApiService,
    private watchlistService: WatchlistService,
    private snackBar: MatSnackBar, // Inject MatSnackBar
    private router: Router
  ) { }

  ngOnInit(): void {
    this.isLoggedIn = this.authService.isLoggedIn();
    if (this.isLoggedIn) {
      this.username = this.authService.getUsername();
    }

    this.searchControl.valueChanges.pipe(
      debounceTime(400),
      distinctUntilChanged(),
      tap(query => {
        if (query && query.length > 1) this.isSearchLoading = true;
      }),
      switchMap(query => {
        if (!query || query.length < 2) {
          this.searchResults = [];
          return [];
        }
        return this.externalApiService.search(query);
      })
    ).subscribe(results => {
      this.searchResults = results;
      this.isSearchLoading = false;
    });
  }

  addToWatchlist(item: MovieSearchResultDto, event?: MouseEvent): void {
    // If the event was passed, stop it from bubbling up (e.g., closing the menu)
    if (event) {
      event.stopPropagation();
    }

    const newItem: CreateWatchlistItemDto = {
      tmdId: item.id,
      itemType: item.type,
    };

    this.watchlistService.createItem(newItem).subscribe({
      next: () => {
        this.snackBar.open(`'${item.title}' was added to your watchlist.`, 'OK', { duration: 3000 });
        this.searchControl.setValue(''); // Clear search on success
      },
      error: (err) => {
        const errorMessage = err.status === 409
          ? `'${item.title}' is already in your watchlist.`
          : 'An error occurred. Please try again.';
        this.snackBar.open(errorMessage, 'OK', { duration: 3000 });
      }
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
  logout(): void {
    this.authService.logout();
    this.isLoggedIn = false; // Update state on logout
    this.router.navigate(['/landing']);
  }
}
