import { ShowTypes } from '../models/showTypes';
import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-show-card',
  imports: [RouterLink],
  templateUrl: './show-card.html',
  styleUrl: './show-card.css',
})
export class ShowCard {
  @Input() show!:ShowTypes;
}
