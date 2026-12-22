import { TestBed } from '@angular/core/testing';
import { Product } from './product';
import { Discount } from '../discount';
import { describe, it, expect, beforeEach, vi } from 'vitest';

// Creating mock service
const mockDiscountService = {
  getDiscountPercentage: vi.fn<() => number>()
};

describe('Product Component', () => {

  let component: Product;

  beforeEach(async () => {

    await TestBed.configureTestingModule({

      imports: [Product],

      providers: [
        {
          provide: Discount,
          useValue: mockDiscountService
        }
      ]

    }).compileComponents();

    const fixture = TestBed.createComponent(Product);

    component = fixture.componentInstance;

  });

  it.each([
    [10, 1800],
    [25, 1500],
    [0, 2000],
    [50, 1000],
    [100, 0]
  ])(
    'should calculate final price for %i percent discount',
    (discount, expectedPrice) => {

      // Set mock discount
      mockDiscountService.getDiscountPercentage
        .mockReturnValue(discount);

      // Call component method
      component.calculate_final_price();

      // Verify result
      expect(component.final_price).toBe(expectedPrice);

    }
  );

});