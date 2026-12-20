import { Component, inject, OnInit } from '@angular/core';
import { ShowTypes } from '../models/showTypes';
import { Show } from '../services/show';
import { ShowCard } from '../show-card/show-card';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-shows',
  imports: [ShowCard, FormsModule],
  templateUrl: './shows.html',
  styleUrl: './shows.css',
})
export class Shows implements OnInit {
  http = inject(Show);
  isLoading = false;
  allshows: ShowTypes[] = [];
  searchText: string = '';
  errorMessage: string = '';

  ngOnInit(): void {
    this.isLoading = true;

    this.http
      .getAllShows()
      .pipe(
        finalize(() => {
          this.isLoading = false;
        }),
      )
      .subscribe({
        next: (response) => {
          this.allshows = response;
          console.log(this.allshows);
        },
        error: (error) => {
          console.log('Error fetching shows', error);
          this.errorMessage = 'Unable to load TV shows. Please try again later.';
        },
      });
  }
  searchShows() {
    this.http.searchShows(this.searchText).subscribe({
      next: (res: any[]) => {
        this.allshows = res.map((item: any) => item.show);
      },
      error: (err: any) => {
        console.log('Search error:', err);
      },
    });
  }
}
