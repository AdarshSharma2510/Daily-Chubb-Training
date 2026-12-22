import { TestBed } from '@angular/core/testing';
import { Library } from './library';
import { describe, it, expect, beforeEach } from 'vitest';

describe('Library', () => {
  let service: Library;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Library);
  });

  it('should return available books', () =>{
    let result = service.getAvailableBooks();
    expect(result).toBe(50);
  });

  it('should add books correctly', () => {
    let result = service.addBooks(10);
    expect(result).toBe(60);
  });

  it('should borrow books correctly', () =>{
    let result = service.borrowBooks(5);
    expect(result).toBe(45);
  });

  it('should reject borrowing more books than available', () => {
    let result = service.borrowBooks(60);
    expect(result).toBe('Reject, count remains ' + service.getAvailableBooks());
  });

  it('should correctly borrow and return books', () => {
    let borrowResult = service.borrowBooks(10);
    expect(borrowResult).toBe(40);
    let returnResult = service.returnBooks(5);
    expect(returnResult).toBe(45);
  });

  it('should correctly check availability of books', () => {
    let result = service.isAvailable(20);
    expect(result).toBe(true);
    result = service.isAvailable(100);
    expect(result).toBe(false);
  });

  it('should add only positive number of books', () => {
    let result = service.addBooks(-5);
    expect(result).toBe('Reject, count remains ' + service.getAvailableBooks())
  });
});
