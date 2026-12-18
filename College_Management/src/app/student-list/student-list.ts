import { Component } from '@angular/core';
import { StudentType } from '../Types/studentTypes';
import { Student } from '../Models/studentsModel';
import { ConcatPipe } from '../pipes/concat-pipe';
import { CountPipe } from '../pipes/Count/count-pipe';
import { HideNoPipe } from '../pipes/hideNo/hide-no-pipe';
import { HideEmailPipe } from '../pipes/hideEmail/hide-email-pipe';
@Component({
  selector: 'app-student-list',
  imports: [ConcatPipe,CountPipe,HideNoPipe,HideEmailPipe],
  templateUrl: './student-list.html',
  styleUrl: './student-list.css',
})
export class StudentList {
  phone:number=9063938163
  email:string="puliamrutha@gmail.com"
  allstudents:StudentType[]=Student;
}
