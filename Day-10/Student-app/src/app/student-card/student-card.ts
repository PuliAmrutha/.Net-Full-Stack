import { Component, inject } from '@angular/core';
import { StudentTypes } from '../Types/studentTYpes';
import { ActivatedRoute } from '@angular/router';
import { StudentData } from '../Data/studentData';

@Component({
  selector: 'app-student-card',
  imports: [],
  templateUrl: './student-card.html',
  styleUrl: './student-card.css',
})
export class StudentCard {

  activatedRoute: any;
  department: any;
  paramsId: any;

  studentInfo: StudentTypes | any;

  allStudents: StudentTypes[] = StudentData;

  constructor() {

    this.activatedRoute = inject(ActivatedRoute);

    this.paramsId = this.activatedRoute.snapshot;
    this.paramsId = Number(this.paramsId.params.id);

    StudentData.map((item) => {
      if (item.id == this.paramsId) {
        this.studentInfo = item;
      }
    });

    this.applyFilters();

  }

  applyFilters() {

    const { department } =
      this.activatedRoute.snapshot.queryParams;

    console.log(department);

    this.allStudents = this.allStudents.filter((item) => {

      if (item.department === department) {
        return item;
      }

      return 0;

    });

  }

}
