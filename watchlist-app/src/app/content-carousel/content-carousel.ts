import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MaterialModule } from '../material.module';
import { ItemCardComponent } from './../item-card/item-card'; // Correctly import the standalone component
import { MovieSearchResultDto } from '../models/external-api-result';
import { WatchlistItemDto } from '../models/watchlist-item';

@Component({
  selector: 'app-content-carousel',
  standalone: true,
  imports: [
    CommonModule,
    MaterialModule,
    ItemCardComponent // <-- This now works because ItemCardComponent is standalone
  ],
  templateUrl: './content-carousel.html',
  styleUrls: ['./content-carousel.css']
})
export class ContentCarouselComponent {
  @Input() title: string = '';
  @Input() items: (MovieSearchResultDto | WatchlistItemDto)[] = [];
  @Output() cardClick = new EventEmitter<any>();
  @Input() showAddButton: boolean = false;
}
