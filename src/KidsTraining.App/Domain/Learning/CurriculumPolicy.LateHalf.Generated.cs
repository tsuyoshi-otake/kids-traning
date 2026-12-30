namespace KidsTraining.App.Domain.Learning;

internal static partial class CurriculumPolicy
{
    private const string GeneratedLateSkills = """
math.g1.kazu
1 ¦ type-number-sequence ¦ operation-1 ¦ operation-2 ¦ operation-3 ¦ operation-4 ¦ operation-5 ¦ operation-6 ¦ operation-7 ¦ operation-8
2 ¦ parts
3 ¦ type-number-sequence
4 ¦ place-value
5 ¦ compare

math.g1.shape
1 ¦ shape-triangle ¦ shape-rectangle
2 ¦ type-shape-trace ¦ shape-cylinder
3 ¦ type-shape-roll ¦ type-shape-trace
4 ¦ type-shape-roll ¦ shape-join ¦ type-shape-trace
5 ¦ shape-join ¦ type-shape-roll ¦ type-shape-trace

math.g1.add
1 ¦ regroup
2 ¦ type-missing-add
3 ¦ type-missing-add
4 ¦ two-steps
5 ¦ two-steps

math.g1.sub
1 ¦ regroup
4 ¦ type-missing-sub
5 ¦ two-steps

math.g1.clock
2 ¦ five-minutes
3 ¦ five-minutes
4 ¦ five-minutes

math.g1.measure
4 ¦ type-compare-gap ¦ type-compare-volume
5 ¦ type-compare-gap ¦ type-compare-volume

math.g1.story
1 ¦ subtract-expression ¦ add-expression ¦ remaining
2 ¦ type-story-shortage
3 ¦ type-story-join ¦ type-story-shortage ¦ difference
4 ¦ type-story-shortage ¦ difference ¦ type-story-in-line
5 ¦ type-story-two-changes ¦ type-story-in-line ¦ difference

math.g1.chart
2 ¦ chart-read
3 ¦ chart-read ¦ type-chart-total
4 ¦ chart-read ¦ chart-plan ¦ type-chart-total

japanese.g1.bun
1 ¦ particle-へ ¦ particle-は
2 ¦ sign-comma ¦ particle-は ¦ particle-へ
3 ¦ sign-range ¦ sign-comma ¦ particle-は ¦ particle-へ
4 ¦ sign-range ¦ sign-comma ¦ particle-は ¦ particle-へ
5 ¦ sign-range ¦ sign-comma ¦ particle-は ¦ particle-へ

japanese.g1.goi
1 ¦ type-counter ¦ type-feeling-reason
2 ¦ type-counter ¦ type-feeling-reason
3 ¦ type-counter ¦ type-feeling-reason
4 ¦ type-counter ¦ type-feeling-reason
5 ¦ type-counter ¦ type-feeling-reason

math.g2.chart
1 ¦ read-table
2 ¦ read-table
3 ¦ chart-read ¦ type-chart-total
4 ¦ chart-read ¦ chart-plan ¦ type-chart-total

math.g2.clock
1 ¦ five-minutes
2 ¦ five-minutes
3 ¦ five-minutes
4 ¦ minute ¦ minutes-after ¦ type-elapsed-hours ¦ type-elapsed-cross-hour ¦ type-minutes-before ¦ type-hour-minute-convert ¦ type-elapsed-minutes
5 ¦ type-weekday ¦ minute ¦ type-elapsed-cross-hour ¦ type-hour-minute-convert ¦ type-elapsed-hours

math.g2.add
1 ¦ regroup
2 ¦ type-missing-add
3 ¦ type-missing-add
4 ¦ regroup
5 ¦ operation-＋

math.g2.sub
1 ¦ regroup
2 ¦ type-missing-sub
3 ¦ type-missing-sub ¦ type-tens-sub-one
4 ¦ regroup ¦ two-steps
5 ¦ regroup ¦ type-hundreds-tens-sub

math.g2.measure
1 ¦ length
2 ¦ length
3 ¦ type-cmmm-sub ¦ type-mm-cmmm ¦ type-cmmm-add ¦ type-length-story ¦ type-capacity-fill ¦ type-length-to-meter
4 ¦ type-length-compare-mm ¦ type-cmmm-sub ¦ type-capacity-fill ¦ type-length-story ¦ type-cmmm-add ¦ type-mm-cmmm ¦ type-length-to-meter
5 ¦ type-ldl-mixed ¦ type-mcm-sub ¦ type-mcm-add ¦ type-length-story ¦ type-cmmm-add ¦ type-cmmm-sub ¦ type-capacity-fill ¦ type-ml-ldl ¦ type-length-compare-mm ¦ type-dl-add ¦ type-dl-sub

math.g2.hissan
1 ¦ column--
2 ¦ column-+
3 ¦ column--
4 ¦ column--
5 ¦ column--

math.g2.story
1 ¦ type-story-join
2 ¦ type-story-tens
3 ¦ type-story-shortage ¦ type-story-reverse ¦ type-story-find-start ¦ type-story-group ¦ type-story-find-change ¦ type-story-inverse-compare ¦ type-story-find-used ¦ type-story-change-money
4 ¦ type-story-reverse ¦ type-story-find-start ¦ type-story-find-change ¦ type-story-in-line ¦ type-story-inverse-compare ¦ type-story-change-money ¦ type-story-find-used
5 ¦ type-story-change-money ¦ type-story-reverse-changes ¦ type-story-find-change ¦ type-story-find-start ¦ type-story-find-used ¦ type-story-inverse-compare ¦ type-story-in-line

math.g2.kazu
1 ¦ type-kanji-num
2 ¦ type-number-line
3 ¦ type-make-1000
4 ¦ type-hundreds-count ¦ type-kanji-num-4
5 ¦ type-make-10000 ¦ type-compare-4digit

math.g2.money
3 ¦ type-price-sum
4 ¦ change
5 ¦ type-price-sum

math.g2.order
4 ¦ type-expr-cmp
5 ¦ type-paren-story

math.g2.groups
5 ¦ type-times-of

math.g2.shape
1 ¦ shape-rectangle ¦ shape-quadrilateral
2 ¦ shape-rightAngle ¦ type-shape-right-angles ¦ type-shape-side-lengths ¦ shape-rightTriangle
3 ¦ shape-box ¦ type-rect-perimeter ¦ type-shape-cut ¦ shape-edges ¦ shape-vertices ¦ type-shape-define
4 ¦ type-box-build ¦ type-rect-perimeter ¦ type-box-edges ¦ type-shape-cut
5 ¦ type-rect-perimeter ¦ type-box-edges ¦ type-shape-cut ¦ type-box-build

math.g2.frac
4 ¦ type-frac-quantity
5 ¦ type-frac-quantity

japanese.g2.bun
1 ¦ 主語 ¦ 述語 ¦ 書きかた ¦ particle-は ¦ particle-へ
2 ¦ 主語 ¦ 述語 ¦ 書きかた ¦ particle-は ¦ particle-へ
3 ¦ sign-range ¦ 主語 ¦ 述語 ¦ 書きかた ¦ particle-は ¦ particle-へ
4 ¦ sign-range ¦ 主語 ¦ 述語 ¦ 書きかた ¦ particle-は ¦ particle-へ
5 ¦ sign-range ¦ 主語 ¦ 述語 ¦ 書きかた ¦ particle-は ¦ particle-へ

japanese.g2.goi
1 ¦ type-counter ¦ type-feeling-reason
2 ¦ type-counter ¦ type-feeling-reason
3 ¦ type-counter ¦ type-feeling-reason
4 ¦ type-counter ¦ type-feeling-reason
5 ¦ type-counter ¦ type-feeling-reason

math.g3.div
1 ¦ group
3 ¦ group
5 ¦ remainder

math.g3.shape
1 ¦ shape-box ¦ shape-rightTriangle ¦ shape-rectangle
2 ¦ shape-circle ¦ shape-equilateral ¦ shape-isosceles ¦ shape-edges ¦ shape-vertices ¦ shape-rightAngle ¦ shape-compass ¦ shape-angle
3 ¦ shape-circle ¦ type-triangle-perimeter ¦ shape-isosceles ¦ shape-equilateral ¦ shape-edges ¦ shape-vertices ¦ shape-rightAngle ¦ shape-compass ¦ shape-angle
4 ¦ type-triangle-missing-side ¦ shape-circle ¦ type-triangle-perimeter ¦ shape-isosceles ¦ shape-rightAngle ¦ shape-edges ¦ shape-vertices
5 ¦ type-triangle-missing-side ¦ shape-circle ¦ type-triangle-perimeter ¦ shape-vertices ¦ shape-edges ¦ shape-isosceles ¦ shape-rightAngle

math.g3.hissan
1 ¦ column--
5 ¦ column-×

math.g3.kazu
3 ¦ divide-ten
5 ¦ sequence

math.g3.add
1 ¦ regroup
2 ¦ type-missing-add
3 ¦ type-missing-add
4 ¦ regroup ¦ type-tens-add-100
5 ¦ operation-＋

math.g3.sub
1 ¦ regroup
2 ¦ type-missing-sub
3 ¦ type-tens-sub-one ¦ type-missing-sub
4 ¦ regroup ¦ two-steps
5 ¦ regroup ¦ type-hundreds-tens-sub

math.g3.clock
1 ¦ five-minutes
2 ¦ five-minutes
3 ¦ five-minutes ¦ minutes-after ¦ type-elapsed-cross-hour ¦ type-minute-second-convert ¦ type-minutes-before ¦ type-hour-minute-convert
4 ¦ minute ¦ type-minute-second-convert ¦ minutes-after ¦ type-minutes-before ¦ type-elapsed-cross-hour ¦ type-hour-minute-convert
5 ¦ minutes-after ¦ type-elapsed-cross-hour ¦ minute ¦ type-hour-minute-convert ¦ type-minute-second-convert ¦ type-minutes-before

math.g3.measure
1 ¦ capacity ¦ mass
2 ¦ mass ¦ type-mass-net ¦ type-distance-left
3 ¦ mass ¦ type-distance-return ¦ type-mass-net ¦ type-distance-left
4 ¦ mass ¦ type-mass-net ¦ type-distance-left ¦ type-distance-return ¦ type-mass-room
5 ¦ mass ¦ type-mass-net ¦ type-mass-room ¦ type-distance-left ¦ type-distance-return

math.g3.story
1 ¦ type-story-combine ¦ type-story-inverse-compare ¦ difference
2 ¦ tape ¦ type-story-inverse-compare ¦ type-story-group ¦ difference ¦ type-story-combine
3 ¦ type-story-shortage ¦ type-story-find-change ¦ type-story-find-start ¦ type-story-reverse ¦ type-story-find-used ¦ type-story-inverse-compare ¦ type-story-change-money ¦ type-story-group
4 ¦ type-story-reverse ¦ type-story-find-start ¦ type-story-change-money ¦ type-story-inverse-compare ¦ type-story-find-change ¦ type-story-find-used ¦ missing-factor
5 ¦ type-story-change-money ¦ type-story-inverse-compare ¦ type-story-find-start ¦ type-story-reverse ¦ type-story-find-change ¦ type-story-find-used ¦ missing-factor

math.g3.order
4 ¦ type-expr-cmp
5 ¦ type-paren-story

math.g3.chart
1 ¦ read-table
2 ¦ read-table
3 ¦ chart-read ¦ type-chart-total
4 ¦ chart-read ¦ type-chart-total ¦ chart-plan

math.g3.money
3 ¦ type-price-sum
4 ¦ change
5 ¦ change

math.g3.groups
5 ¦ type-times-of

japanese.g3.bun
1 ¦ かざる ¦ 書きかた ¦ 主語 ¦ 述語 ¦ particle-は ¦ particle-へ
2 ¦ かざる ¦ 書きかた ¦ 主語 ¦ 述語 ¦ particle-は ¦ particle-へ
3 ¦ かざる ¦ 書きかた ¦ sign-range ¦ 主語 ¦ 述語 ¦ particle-は ¦ particle-へ
4 ¦ かざる ¦ 書きかた ¦ sign-range ¦ 主語 ¦ 述語 ¦ particle-は ¦ particle-へ
5 ¦ かざる ¦ 書きかた ¦ sign-range ¦ 主語 ¦ 述語 ¦ particle-は ¦ particle-へ

japanese.g3.goi
1 ¦ type-counter ¦ いみ ¦ じてん
2 ¦ type-counter ¦ いみ ¦ じてん
3 ¦ type-counter ¦ いみ ¦ じてん
4 ¦ type-counter ¦ いみ ¦ じてん
5 ¦ type-counter ¦ いみ ¦ じてん

social.g3.shakai
1 ¦ map-direction ¦ map-symbols
2 ¦ shop-sales-planning ¦ shop-display ¦ production-process
3 ¦ school-route-support ¦ report-location
4 ¦ historical-sources
5 ¦ change-in-counts ¦ timeline-evidence

science.g3.rika
1 ¦ weight-parts
2 ¦ fair-comparison ¦ force-distance
3 ¦ closed-circuit ¦ electric-conductors ¦ magnetic-material
4 ¦ butterfly-growth ¦ butterfly-feeding
5 ¦ shadow-records ¦ fair-comparison

english.g3.eigo
1 ¦ count-forward ¦ request-color
2 ¦ color-and-item ¦ request-food ¦ number-and-item
3 ¦ ask-profile ¦ greet-and-ask
4 ¦ say-mine ¦ say-have ¦ say-like ¦ say-can
5 ¦ reply-ability ¦ reply-preference ¦ reply-detail ¦ reply-age ¦ ask-from-answer ¦ say-mine ¦ say-have ¦ say-like ¦ say-can

integrated.g3.sougou
1 ¦ question-time ¦ question-count
2 ¦ choose-source ¦ repeated-observation ¦ survey-consistency
4 ¦ support-claim ¦ count-increase
5 ¦ sample-limits ¦ verify-records ¦ survey-consistency
""";
}
