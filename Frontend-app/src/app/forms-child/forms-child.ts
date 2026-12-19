import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-forms-child',
  imports: [FormsModule],
  templateUrl: './forms-child.html',
  styleUrl: './forms-child.css',
})
export class FormsChild {
@Output() details = new EventEmitter<any>();
firstname = '';
secondname = '';
SendData() {
  this.details.emit({
    firstname: this.firstname,
    secondname: this.secondname,
  });
}
}
