import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Transakcije } from './transakcije';

describe('Transakcije', () => {
  let component: Transakcije;
  let fixture: ComponentFixture<Transakcije>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Transakcije],
    }).compileComponents();

    fixture = TestBed.createComponent(Transakcije);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
