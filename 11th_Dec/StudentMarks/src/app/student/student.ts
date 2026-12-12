import { Component, input, output} from '@angular/core';

@Component({
  imports: [],
  selector: 'app-student',
  styleUrl: './student.css',
  templateUrl: './student.html',
})
export class Student {
  mathematics = input<number>(0);
  science = input<number>(0);
  english = input<number>(0);

  mathematicsUpdated = output<number>();
  scienceUpdated = output<number>();
  englishUpdated = output<number>();

  resetRequested = output<void>();
  increaseMathematics() {
    this.mathematicsUpdated.emit(this.mathematics() + 1);
  }

  increaseScience() {
    this.scienceUpdated.emit(this.science() + 1);
  }

  increaseEnglish() {
    this.englishUpdated.emit(this.english() + 1);
  }

  decreaseMathematics() {
    this.mathematicsUpdated.emit(this.mathematics() - 1);
  }

  decreaseScience() {
    this.scienceUpdated.emit(this.science() - 1);
  }

  decreaseEnglish() {
    this.englishUpdated.emit(this.english() - 1);
  }
  resetMarks() {
    this.resetRequested.emit();
  }
}
