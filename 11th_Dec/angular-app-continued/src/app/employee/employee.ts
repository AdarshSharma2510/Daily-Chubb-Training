import { Component, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
// export class Employee {
//   // salary = 85000;

//   // increaseSalary()
//   // {
//   //   this.salary += 5000;
//   // }
//   // decreaseSalary()
//   // {
//   //   this.salary -= 5000;
//   // }
//   // resetSalary()
//   // {
//   //   this.salary = 85000;
//   // }

//   // One way data binding - Interpolation
//   // Two way Data Binding - ngModel
//   employeeId = 101;
//   employeeName = 'Rahul Sharma';
//   designation = 'Software Architect';
//   experience = 18;
//   salary = 85000;
//   department = 'IT';

//   // After getting the data from the frontend

// }


export class Employee {

  employeeName = input<string>('');
  salary = input<number>(0);
  department = input<string>('');

  salaryChanged = output<number>();

  increaseSalary() {
    let newSalary = this.salary() + 5000;

    this.salaryChanged.emit(newSalary); 
  }
  decreaseSalary() {
    let newSalary = this.salary() - 5000;

    this.salaryChanged.emit(newSalary);
  }
}