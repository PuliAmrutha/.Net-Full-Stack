import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ShowTypes } from '../models/showTypes';
import { EpisodeTypes } from '../models/episodestypes';

@Injectable({
  providedIn: 'root',
})
export class Show {
  http = inject(HttpClient);

  // Get all shows
  getAllShows() {
    return this.http.get<ShowTypes[]>('https://api.tvmaze.com/shows?page=0');
  }

  // Search shows
  searchShows(name: string) {
    return this.http.get<any[]>(`https://api.tvmaze.com/search/shows?q=${name}`);
  }
  getShowById(id: number) {
    return this.http.get<ShowTypes>(`https://api.tvmaze.com/shows/${id}`);
  }
  getEpisodesByShowId(id: number) {
    return this.http.get<EpisodeTypes[]>(`https://api.tvmaze.com/shows/${id}/episodes`);
  }
}
