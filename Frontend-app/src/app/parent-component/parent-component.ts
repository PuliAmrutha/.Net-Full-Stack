import { Component } from '@angular/core';
import { ChildComponent } from '../child-component/child-component';

@Component({
  selector: 'app-parent-component',
  imports: [ChildComponent],
  templateUrl: './parent-component.html',
  styleUrl: './parent-component.css',
})
export class ParentComponent {
  studentDetails={
    firstname:"puli",
    middlename:"Amrutha",
    lastname:"reddy",
    roll:"23I9",
    skills:["python,java,js,ts,angular"]
  }
  Projects={
    python:"Fake news"
  }
  message:string="";
  receiveData(data:string){
    this.message=data;
  }
}
