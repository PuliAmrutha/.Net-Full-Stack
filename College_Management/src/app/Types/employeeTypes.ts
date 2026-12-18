import { AddressType } from "./addressTypes";
import { CourseType } from "./courseTypes";
export interface EmployeeType {
  courseDetails: CourseType;
  workExperience: string;
  city: string;
  companyName: string;
  startDate: string;
  address: AddressType;
}
