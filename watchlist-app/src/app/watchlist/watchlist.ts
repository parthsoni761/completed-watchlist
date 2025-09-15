import { Component, OnInit } from '@angular/core';
import { CommonModule, LowerCasePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WatchlistService } from '../services/watchlist.service';
// CORRECTED: Added UpdateWatchlistItemDto to the import list
import { WatchlistItemDto, WatchListItemDtoPaginatedResult, UpdateWatchlistItemDto } from '../models/watchlist-item';
import { MaterialModule } from '../material.module';
import { ItemCardComponent } from '../item-card/item-card';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatDialog } from '@angular/material/dialog';
import { WatchlistDialogComponent } from '../watchlist-dialog/watchlist-dialog';

@Component({
  selector: 'app-watchlist',
  standalone: true,
  imports: [CommonModule, FormsModule, MaterialModule, ItemCardComponent, MatPaginator, LowerCasePipe],
  templateUrl: './watchlist.html',
  styleUrls: ['./watchlist.css']
})
export class WatchlistComponent implements OnInit {
  public watchlistItems: WatchlistItemDto[] = [];
  public isLoading = true;
  public viewMode: 'grid' | 'table' = 'table';
  public filters = { status: '', type: '', genre: '' };
  public pageNumber = 1;
  public pageSize = 12;
  public totalItems = 0;
  displayedColumns: string[] = ['posterUrl', 'title', 'itemType', 'genres', 'releaseYear', 'userRating', 'status', 'actions'];

  constructor(
    private watchlistService: WatchlistService,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void { this.loadWatchlist(); }

  loadWatchlist(): void {
    this.isLoading = true;
    this.watchlistService.getWatchlist(this.filters, this.pageNumber, this.pageSize).subscribe({
      next: (result: WatchListItemDtoPaginatedResult) => {
        this.watchlistItems = result.items;
        this.totalItems = result.totalCount;
        this.isLoading = false;
      },
      error: (err: any) => {
        console.error("Failed to load watchlist", err);
        this.isLoading = false;
      }
    });
  }

  trackById(index: number, item: WatchlistItemDto): number { return item.id; }
  onFilterChange(): void { this.pageNumber = 1; this.loadWatchlist(); }
  onPageChange(event: PageEvent): void {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadWatchlist();
  }

  openEditDialog(itemToEdit: WatchlistItemDto): void {
    const dialogRef = this.dialog.open(WatchlistDialogComponent, {
      width: '450px',
      data: { item: itemToEdit, isEditing: true }
    });
    dialogRef.afterClosed().subscribe((result: UpdateWatchlistItemDto) => {
      if (result) {
        this.watchlistService.updateItem(itemToEdit.id, result).subscribe(() => {
          this.loadWatchlist();
        });
      }
    });
  }

  onDeleteItem(itemToDelete: WatchlistItemDto): void {
    if (confirm(`Are you sure you want to delete "${itemToDelete.title}"?`)) {
      this.watchlistService.deleteItem(itemToDelete.id).subscribe(() => {
        this.loadWatchlist();
      });
    }
  }



  // Implemented Export to CSV function
  exportToCsv(): void {
    if (this.watchlistItems.length === 0) {
      return;
    }
    const headers = ['Title', 'Type', 'Genres', 'ReleaseYear', 'Status', 'YourRating'];
    const csvRows = [headers.join(',')];

    for (const item of this.watchlistItems) {
      const row = [
        `"${item.title}"`,
        item.itemType,
        `"${item.genres}"`,
        item.releaseYear,
        item.status,
        item.userRating || 'N/A'
      ].join(',');
      csvRows.push(row);
    }

    const csvContent = csvRows.join('\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);
    link.setAttribute('href', url);
    link.setAttribute('download', 'watchlist.csv');
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }
}
