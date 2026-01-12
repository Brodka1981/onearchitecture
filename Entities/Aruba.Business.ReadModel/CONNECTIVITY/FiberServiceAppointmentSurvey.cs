using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceAppointmentSurvey
    {
        public int SurveyId { get; set; }
        public int FiberServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public DateTime? SurveySentOnUtc { get; set; }
    }
}
