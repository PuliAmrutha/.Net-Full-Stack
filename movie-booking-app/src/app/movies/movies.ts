import { Component } from '@angular/core';
import { MovieType } from '../Types/moviesTypes';
import { movieData, showTimings } from '../Models/movieData';
import { TrendingMovieDirective } from '../directives/app-trending-movie';
import { AppMovieHighlight } from '../directives/app-movie-highlight';
import { CommonModule, CurrencyPipe } from '@angular/common';

@Component({
  selector: 'app-movies',
  imports: [TrendingMovieDirective,AppMovieHighlight,CommonModule,CurrencyPipe],
  templateUrl: './movies.html',
  styleUrl: './movies.css',
})
export class Movies {
  movies:MovieType[]=movieData;
  showtimings:string[]=showTimings;
}
