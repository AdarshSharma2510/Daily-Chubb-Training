import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Employee } from './employee';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  employeeService = inject(Employee);
  employees = this.employeeService.getEmployees();
}
