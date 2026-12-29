import { Component, OnInit, signal } from '@angular/core';
import { EmployeeService } from '../../services/employee';
import { Employee } from '../../models/employee';

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [],
  templateUrl: './employees.html'
})
export class Employees implements OnInit {

  employees = signal<Employee[]>([]);

  constructor(private employeeService: EmployeeService) {}

  ngOnInit(): void {
    console.log('Employees component loaded');

    this.employeeService.getEmployees().subscribe({
      next: (data) => {
        console.log('Received data:', data);

        this.employees.set(data);

        console.log('Employees assigned:', this.employees());
      },
      error: (err) => {
        console.error('Error:', err);
      }
    });
  }
}