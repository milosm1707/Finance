import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Sef } from './sef';

describe('Sef', () => {
  let component: Sef;
  let fixture: ComponentFixture<Sef>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Sef],
    }).compileComponents();

    fixture = TestBed.createComponent(Sef);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
