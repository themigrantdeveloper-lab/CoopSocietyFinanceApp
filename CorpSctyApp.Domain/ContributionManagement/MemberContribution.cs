using CorpSctyApp.Domain.Common;
using CorpSctyApp.Domain.CSMemberManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain.ContributionManagement
{
    public class MemberContribution : BaseEntityAlias
    {
        public string ContributionCode { get; set; }
        public DateTime DateStarted { get; set; }
        public DateTime? DateCompleted { get; set; }
        public ContributionStatus ContributionStatus { get; set; }
        public bool IsPaid { get; set; }

        //Other

        public decimal TotalAmountPaid
        {
            get
            {
                if (this.MemberContributionPayments != null)
                {
                    if (this.MemberContributionPayments.Count > 0)
                    {
                        decimal __totalAmount = 0;
                        var _memberContributionPayments = MemberContributionPayments.Where(x => x.isDelete == false);
                        foreach (var payment in _memberContributionPayments)
                        {
                            __totalAmount = Decimal.Add(__totalAmount, payment.Amount);
                        }
                        return __totalAmount;
                    }
                    return 0;
                }
                return 0;
            }
        }

        public decimal TotalAmountExpected
        {
            get
            {
                
                decimal _totalAmount = 0;
                if (this.ContributionPackageCost != null)
                {
                    if (this.PeriodicContribution != null)
                    {
                        if (this.PeriodicContribution.ContributionPackage != null)
                        {
                            var _duration = this.PeriodicContribution.ContributionPackage.TimePeriod;
                            var _durationType = this.PeriodicContribution.ContributionPackage.TimePeriodType;
                            
                            decimal _timePeriodType = 1;
                            if ((int)_durationType ==  1)
                            {
                                _timePeriodType = 7;
                            }
                            if ((int)_durationType == 2)
                            {
                                _timePeriodType = Convert.ToDecimal(30.42);
                            }
                            if ((int)_durationType == 3)
                            {
                                _timePeriodType = 365;
                            }

                            var _periodicFee = this.ContributionPackageCost.Fee;
                            decimal _period = (int)this.ContributionPackageCost.PaymentType;

                            if (_period == 30)
                            {
                                _period = Convert.ToDecimal(30.42);
                            }

                            var _durationFee = Decimal.Multiply(_duration, _periodicFee);


                            var _totalPeriodicFee = Decimal.Divide(_timePeriodType, _period);

                            return _totalAmount = Decimal.Multiply(_durationFee, _totalPeriodicFee);

                            
                        }
                        return _totalAmount;
                    }
                    return _totalAmount;
                }
                return _totalAmount;
            }
        }

        public decimal Balance
        {
            get
            {
                return Decimal.Subtract(this.TotalAmountExpected, this.TotalAmountPaid);
            }
        }
        public bool IsOngoing
        {
            get
            {
                if ((int)this.ContributionStatus < 2)
                {
                    return true;
                }
                return false;
            }
        }

        //Entity Mapping
        public Guid AccountId { get; set; }
        public virtual Account Account { get; set; }
        public Guid ContributionPackageCostId { get; set; }
        public virtual ContributionPackageCost ContributionPackageCost { get; set; }
        public Guid PeriodicContributionId { get; set; }
        public virtual PeriodicContribution PeriodicContribution { get; set; }
        public virtual ICollection<MemberContributionPayment> MemberContributionPayments { get; set; }

    }
}
