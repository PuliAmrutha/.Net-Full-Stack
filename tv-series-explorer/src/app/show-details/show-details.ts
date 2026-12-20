import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';

import { Show } from '../services/show';
import { ShowTypes } from '../models/showTypes';


@Component({
  selector: 'app-show-details',
  imports: [
    DatePipe,
    RouterLink,
  ],
  templateUrl: './show-details.html',
  styleUrl: './show-details.css',
})
export class ShowDetails implements OnInit {
  route = inject(ActivatedRoute);
  http = inject(Show);

  show?: ShowTypes;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.http.getShowById(id).subscribe({
      next: (response) => {
        this.show = response;
        console.log(this.show);
      },
      error: (error) => {
        console.log('Error fetching show details', error);
      },
    });
  }
}
