import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

import { 
  of, 
  interval 
} from 'rxjs';

import { 
  map, 
  filter, 
  take 
} from 'rxjs/operators';

@Component({
  selector: 'app-rxjs',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './rxjs.html',
  styleUrl: './rxjs.css'
})
export class Rxjs {

  squareResult: number[] = [];
  salaryResult: number[] = [];
  intervalResult: number[] = [];
  multiplesResult: number[] = [];
  evenSquareResult: number[] = [];

  // 1. of() and map() - Square of five numbers
  calculateSquares() {
    this.squareResult = [];

    of(2, 3, 4, 5, 6)
      .pipe(
        map(num => num * num)
      )
      .subscribe(result => {
        this.squareResult.push(result);
      });
  }

  // 2. filter() - Salaries greater than 50000
  filterSalaries() {
    this.salaryResult = [];

    of(25000, 45000, 55000, 75000, 90000, 40000)
      .pipe(
        filter(salary => salary > 50000)
      )
      .subscribe(salary => {
        this.salaryResult.push(salary);
      });
  }

  // 3. interval() and take() - Generate ten numbers
  generateNumbers() {
    this.intervalResult = [];

    interval(1000)
      .pipe(
        take(10)
      )
      .subscribe(num => {
        this.intervalResult.push(num + 1);
      });
  }

  // 4. Multiples of 5 every second
  generateMultiples() {
    this.multiplesResult = [];

    interval(1000)
      .pipe(
        map(num => (num + 1) * 5),
        take(10)
      )
      .subscribe(num => {
        this.multiplesResult.push(num);
      });
  }

  // 5. Generate even numbers, square them, take five
  generateEvenSquares() {
    this.evenSquareResult = [];

    interval(1000)
      .pipe(
        map(num => num + 1),
        filter(num => num % 2 === 0),
        map(num => num * num),
        take(5)
      )
      .subscribe(num => {
        this.evenSquareResult.push(num);
      });
  }

}
