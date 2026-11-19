import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Kategorije } from './kategorije';

describe('Kategorije', () => {
  let component: Kategorije;
  let fixture: ComponentFixture<Kategorije>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Kategorije],
    }).compileComponents();

    fixture = TestBed.createComponent(Kategorije);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
