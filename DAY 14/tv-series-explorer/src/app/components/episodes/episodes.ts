
import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Episode } from '../../interfaces/show';
import { ShowService } from '../../services/show';
import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';

@Component({
  selector: 'app-episodes',
  standalone: true,
  imports: [
    RouterLink,
    FormsModule,
    RuntimeFormatPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './episodes.html',
  styleUrl: './episodes.css'
})
export class Episodes implements OnInit {

  public route = inject(ActivatedRoute);
  private showService = inject(ShowService);

  episodes: Episode[] = [];
  filteredEpisodes: Episode[] = [];
  seasons: number[] = [];
  selectedSeason = '';

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.errorMessage = 'Invalid show ID.';
      return;
    }

    this.loading = true;

    this.showService.getEpisodesByShowId(id).subscribe({
      next: (data) => {
        this.episodes = data;

        this.seasons = [
          ...new Set(data.map(episode => episode.season))
        ].sort((a, b) => a - b);

        this.applySeasonFilter();
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load episodes.';
        this.loading = false;
      }
    });
  }

  applySeasonFilter(): void {
    if (!this.selectedSeason) {
      this.filteredEpisodes = this.episodes;
    } else {
      this.filteredEpisodes = this.episodes.filter(
        episode => episode.season === Number(this.selectedSeason)
      );
    }
  }
}
