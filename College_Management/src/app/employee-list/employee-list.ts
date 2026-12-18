import { Component } from '@angular/core';
import { EmployeeType } from '../Types/employeeTypes';
import { employeeData } from '../Models/employeeModel';
import { JsonPipe } from '@angular/common';

@Component({
  selector: 'app-employee-list',
  imports: [],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css',
})
export class EmployeeList {
  allempoyees:EmployeeType[]=employeeData;
}
