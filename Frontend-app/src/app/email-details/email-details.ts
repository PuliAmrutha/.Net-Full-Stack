import { Component, ViewChild } from '@angular/core';
import { SendEmail } from '../send-email/send-email';

@Component({
  selector: 'app-email-details',
  imports: [SendEmail],
  templateUrl: './email-details.html',
  styleUrl: './email-details.css',
})
export class EmailDetails {

  @ViewChild(SendEmail) child!: SendEmail;

  message: any = "";

  receivedata() {
    this.message = this.child.senddat();
  }
}
