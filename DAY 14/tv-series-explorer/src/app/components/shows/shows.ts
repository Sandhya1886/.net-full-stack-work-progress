
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ShowService } from '../../services/show';
import { Show } from '../../interfaces/show';
import { ShowCard } from '../show-card/show-card';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [FormsModule, ShowCard],
  templateUrl: './shows.html',
  styleUrl: './shows.css'
})
export class Shows implements OnInit {

  private showService = inject(ShowService);

  shows: Show[] = [];
  filteredShows: Show[] = [];

  searchText = '';
  selectedLanguage = '';
  selectedGenre = '';
  selectedStatus = '';
  minimumRating = '';

  languages: string[] = [];
  genres: string[] = [];

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadShows();
  }

  loadShows(): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getAllShows().subscribe({
      next: (data) => {
        this.shows = data;
        this.createFilterOptions();
        this.applyFilters();
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load TV shows. Please try again.';
        this.loading = false;
      }
    });
  }

  createFilterOptions(): void {
    this.languages = [
      ...new Set(
        this.shows
          .map(show => show.language)
          .filter((language): language is string => !!language)
      )
    ].sort();

    this.genres = [
      ...new Set(this.shows.flatMap(show => show.genres))
    ].sort();
  }

  searchShows(): void {
    if (!this.searchText.trim()) {
      this.loadShows();
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.showService.searchShows(this.searchText.trim()).subscribe({
      next: (results) => {
        this.shows = results.map(item => item.show);
        this.createFilterOptions();
        this.applyFilters();
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Search failed. Please try again.';
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    this.filteredShows = this.shows.filter(show => {

      const languageMatch =
        !this.selectedLanguage ||
        show.language === this.selectedLanguage;

      const genreMatch =
        !this.selectedGenre ||
        show.genres.includes(this.selectedGenre);

      const statusMatch =
        !this.selectedStatus ||
        show.status === this.selectedStatus;

      const ratingMatch =
        !this.minimumRating ||
        (show.rating?.average ?? 0) >= Number(this.minimumRating);

      return languageMatch &&
        genreMatch &&
        statusMatch &&
        ratingMatch;
    });
  }

  resetFilters(): void {
    this.searchText = '';
    this.selectedLanguage = '';
    this.selectedGenre = '';
    this.selectedStatus = '';
    this.minimumRating = '';

    this.loadShows();
  }
}
