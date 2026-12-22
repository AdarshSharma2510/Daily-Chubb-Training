import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Temperature } from './temperature';
import { describe, it, expect, beforeEach } from 'vitest';

describe('Temperature', () => {
  let component: Temperature;
  let fixture: ComponentFixture<Temperature>;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [Temperature],
    });

    fixture = TestBed.createComponent(Temperature);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should intially display 24', () => {
    expect(component.count()).toBe(24);
  });

  it('should increase the count', () => {
    component.increase();
    expect(component.count()).toBe(25);
  });
  
  it('should decrease the count', () => {
    component.decrease();
    expect(component.count()).toBe(23);
  });

  it('should increase twice and reset ', () => {
    component.increase();
    component.increase();
    component.reset();
    expect(component.count()).toBe(24);
  });

  it('should not increase above 30', () => {
    for (let i = 0; i < 10; i++) {
      component.increase();
    }
    expect(component.count()).toBe(30); 
  });

  it('should not decrease below 16', () => {
    for (let i = 0; i < 10; i++) {
      component.decrease();
    }
    expect(component.count()).toBe(16);
  });

  it('should increment when button is clicked', () => {
    let button = fixture.nativeElement.querySelector('#increase');
    button.click();
    fixture.detectChanges();
    let heading = fixture.nativeElement.querySelector('#count');
    expect(heading.textContent).toBe('25');
  })

  it('should decrement when button is clicked', () => {
    let button = fixture.nativeElement.querySelector('#decrease');
    button.click();
    fixture.detectChanges();
    let heading = fixture.nativeElement.querySelector('#count');
    expect(heading.textContent).toBe('23');
  });

  it('should reset when button is clicked', () => {
    let button = fixture.nativeElement.querySelector('#reset');
    button.click();
    fixture.detectChanges();
    let heading = fixture.nativeElement.querySelector('#count');
    expect(heading.textContent).toBe('24');
  });

  
});
