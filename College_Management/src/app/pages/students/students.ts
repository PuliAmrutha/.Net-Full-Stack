import { Component } from '@angular/core';
import { Student } from '../../Models/studentsModel';
import { StudentType } from '../../Types/studentTypes';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-students',
  imports: [CommonModule],
  templateUrl: './students.html',
  styleUrl: './students.css',
})
export class Students {
  allstudents: StudentType[] = Student;
  constructor() {
    this.allstudents.filter((student) => {
      return student.result === 'Pass';
    });
  }
}
