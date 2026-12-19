import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { ParentComponent } from './parent-component/parent-component';
import { FormsDetails } from './forms-details/forms-details';
import { EmailDetails } from './email-details/email-details';

@Component({
  selector: 'app-root',
  imports: [CommonModule,ParentComponent,FormsDetails,EmailDetails],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  isDisplayval = true;
}
