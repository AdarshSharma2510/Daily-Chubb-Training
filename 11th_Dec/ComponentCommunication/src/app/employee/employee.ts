import { Component, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
export class Employee {
  name = input<string>('');
  salary = input<number>(0);
  department = input<string>('');

  salaryChanged = output<number>();

  increaseSalary()
  {
    let newSalary = this.salary() + 5000;
    this.salaryChanged.emit(newSalary);
  }
  decreaseSalary()
  {
    let newSalary = this.salary() - 5000;
    this.salaryChanged.emit(newSalary);
  }
  resetSalary()
  {
    let newSalary = 85000;
    this.salaryChanged.emit(newSalary);
  }
}