import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Subscriber } from './subscriber/subscriber';

@Component({
  imports: [RouterOutlet, Subscriber],
  selector: 'app-root',
  styleUrls: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('MultipleSubscribers');
}
