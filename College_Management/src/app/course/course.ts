import { Component } from '@angular/core';
import { CourseType } from '../Types/courseTypes';
import { courseData } from '../Models/courseModel';

@Component({
  selector: 'app-course',
  imports: [],
  templateUrl: './course.html',
  styleUrl: './course.css',
})
export class Course {
  allcourse:CourseType[]=courseData;
}
