import { JsonPipe } from '@angular/common';
import { Component, EventEmitter,  Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-child-component',
  imports: [JsonPipe,FormsModule],
  templateUrl: './child-component.html',
  styleUrl: './child-component.css',
})
export class ChildComponent {
@Input('student') parentDetails:any;
phoneno:any;
@Input('pro') projects:any;
@Output() booking =new EventEmitter<string>();
bookingTickets(){
    this.booking.emit("tickets booked success")
}
}
