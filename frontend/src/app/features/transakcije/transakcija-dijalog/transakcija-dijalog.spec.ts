import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransakcijaDijalog } from './transakcija-dijalog';

describe('TransakcijaDijalog', () => {
  let component: TransakcijaDijalog;
  let fixture: ComponentFixture<TransakcijaDijalog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TransakcijaDijalog],
    }).compileComponents();

    fixture = TestBed.createComponent(TransakcijaDijalog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
