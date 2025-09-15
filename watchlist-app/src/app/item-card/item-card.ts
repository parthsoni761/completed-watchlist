import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MaterialModule } from '../material.module';
import { MatSnackBar } from '@angular/material/snack-bar';

import { WatchlistService } from '../services/watchlist.service';
import { CreateWatchlistItemDto } from '../models/watchlist-item';
import { MovieSearchResultDto } from '../models/external-api-result';
import { WatchlistItemDto } from '../models/watchlist-item';


@Component({
  selector: 'app-item-card',
  standalone: true,
  imports: [CommonModule, MaterialModule],
  templateUrl: './item-card.html',
  styleUrls: ['./item-card.css']
})
export class ItemCardComponent {
  @Input() item!: MovieSearchResultDto | WatchlistItemDto;
  @Output() cardClick = new EventEmitter<void>();
  @Input() showAddButton: boolean = false;

  constructor(
    private watchlistService: WatchlistService,
    private snackBar: MatSnackBar
  ) { }

  addToWatchlist(event: MouseEvent): void {
    event.stopPropagation();

    // Handles both MovieSearchResultDto (which has .id) and WatchlistItemDto (which has .tmdId)
    const tmdId = 'tmdId' in this.item ? this.item.tmdId : this.item.id;

    // --- THIS IS THE FIX ---
    // Handles both MovieSearchResultDto (which has .type) and WatchlistItemDto (which has .itemType)
    const itemType = 'type' in this.item ? this.item.type : this.item.itemType;

    if (!tmdId || !itemType) {
      console.error("Item is missing ID or Type and cannot be added.", this.item);
      this.snackBar.open('Error: Could not add item.', 'Dismiss', { duration: 3000 });
      return;
    }

    const newItem: CreateWatchlistItemDto = {
      tmdId: tmdId,
      itemType: itemType,
    };

    this.watchlistService.createItem(newItem).subscribe({
      next: () => {
        this.snackBar.open(`'${this.item.title}' was added to your watchlist!`, 'Dismiss', {
          duration: 3000,
          panelClass: 'success-snackbar'
        });
      },
      error: (err) => {
        console.error("Failed to add item to watchlist", err);
        const errorMessage = err.status === 409
          ? `'${this.item.title}' is already in your watchlist.`
          : 'An error occurred. Please try again.';
        this.snackBar.open(errorMessage, 'Dismiss', { duration: 3000 });
      }
    });
  }
}
