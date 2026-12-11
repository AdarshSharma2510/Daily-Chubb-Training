import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
export class Employee {
  employeeId = 101;
  employeeName = 'John Doe';
  designation = 'Software Engineer';
  department = 'IT';
  experience = 5;
  salary = 70000;

  isDisabled = false;
  website = "https://angular.dev";
}
