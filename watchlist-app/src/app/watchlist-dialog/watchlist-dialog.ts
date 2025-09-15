import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MaterialModule } from '../material.module';
import { WatchlistItemDto, UpdateWatchlistItemDto } from '../models/watchlist-item'; // <-- Ensure this is correct

@Component({
  selector: 'app-watchlist-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MaterialModule],
  templateUrl: './watchlist-dialog.html',
  styleUrls: ['./watchlist-dialog.css']
})
export class WatchlistDialogComponent {
  public itemForm: FormGroup;
  public isEditing: boolean;

  constructor(
    public dialogRef: MatDialogRef<WatchlistDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { item: WatchlistItemDto, isEditing: boolean },
    private fb: FormBuilder
  ) {
    this.isEditing = data.isEditing;
    const item = data.item;

    // This form now correctly uses the fields from UpdateWatchlistItemDto
    this.itemForm = this.fb.group({
      status: [item.status, Validators.required],
      isFavorite: [item.isFavorite],
      userRating: [item.userRating, [Validators.min(0), Validators.max(10)]], // Assuming a 0-10 scale
      completedEpisodes: [item.completedEpisodes, [Validators.min(0)]],
    });

    // Disable episode editing if the item is not a TV show
    if (item.itemType?.toLowerCase() !== 'tv') {
      this.itemForm.get('completedEpisodes')?.disable();
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }

  onSave(): void {
    if (this.itemForm.valid) {
      const result: UpdateWatchlistItemDto = this.itemForm.getRawValue();
      this.dialogRef.close(result);
    }
  }
}
