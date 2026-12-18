import { Component, signal } from '@angular/core';
import { Students } from './pages/students/students';
import { StudentList } from './student-list/student-list';
import { Course } from './course/course';
import { EmployeeList } from './employee-list/employee-list';

@Component({
  imports:[Students,StudentList,Course,EmployeeList],
  selector: 'app-root',
  templateUrl:"./app.html",
  styleUrl:"./app.css"
})
export class App {
  protected readonly title = signal('College_Management');
  name="Amrutha's College"
}
