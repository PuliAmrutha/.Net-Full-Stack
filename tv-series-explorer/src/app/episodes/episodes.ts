
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { Show } from '../services/show';

import { RatingStatusPipe } from '../pipes/rating-status-pipe';
import { RuntimeFormatPipe } from '../pipes/runtime-format-pipe';
import { GenreFormatPipe } from '../pipes/genre-format-pipe';
import { ShowStatusPipe } from '../pipes/show-status-pipe';
import { ShortDescriptionPipe } from '../pipes/short-description-pipe';
import { EpisodeTypes } from '../models/episodestypes';

@Component({
  selector: 'app-episodes',
  imports: [
    FormsModule,
    RouterLink,
    RuntimeFormatPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './episodes.html',
  styleUrl: './episodes.css',
})
export class Episodes implements OnInit {

  route = inject(ActivatedRoute);
  http = inject(Show);

  showId = 0;

  episodes: EpisodeTypes[] = [];
  filteredEpisodes: EpisodeTypes[] = [];

  selectedSeason: string = '';

  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {

    this.showId = Number(this.route.snapshot.paramMap.get('id'));

    this.isLoading = true;

    this.http.getEpisodesByShowId(this.showId).subscribe({

      next: (response) => {
        this.episodes = response;
        this.filteredEpisodes = response;
        this.isLoading = false;
      },

      error: (error) => {
        console.log('Error fetching episodes', error);
        this.errorMessage = 'Unable to load episodes. Please try again.';
        this.isLoading = false;
      }

    });
  }

  get seasons(): number[] {
    return [...new Set(
      this.episodes.map(episode => episode.season)
    )].sort((a, b) => a - b);
  }

  filterBySeason(): void {

    if (this.selectedSeason === '') {
      this.filteredEpisodes = this.episodes;
    }
    else {
      this.filteredEpisodes = this.episodes.filter(
        episode => episode.season === Number(this.selectedSeason)
      );
    }

  }

}
