import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Student } from './student/student';
 
@Component({
  imports: [RouterOutlet, Student],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  name = 'Adarsh Sharma';
  total_marks = 225;
  percentage = 75;
  result = "Pass";

  mathematics = 75;
  science = 75;
  english = 75;

  updateMathematics(value: number) {
    this.mathematics = value;
    this.updateMetrics(this.mathematics, this.science, this.english);
  }

  updateScience(value: number) {
    this.science = value;
    this.updateMetrics(this.mathematics, this.science, this.english);
  }

  updateEnglish(value: number) {
    this.english = value;
    this.updateMetrics(this.mathematics, this.science, this.english);
  }

  updateMetrics(mathematics: number, science: number, english: number) {
    this.total_marks = mathematics + science + english;
    this.percentage = this.total_marks / 3;
    this.result = this.percentage >= 40 ? "Pass" : "Fail";
  }
  resetMarks() {
    this.mathematics = 75;
    this.science = 80;
    this.english = 85;

    this.updateMetrics(
      this.mathematics,
      this.science,
      this.english
    );
  }
}
